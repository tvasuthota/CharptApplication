using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using CharptApp.Infra;
using CharptApp;
using System.Security.Authentication;
using System.Text.Json;
using CharptApp.Models;

namespace CharptApp.Infra
{
    public class JWTService
    {
        protected IConfiguration _config { get; set; }
        public string SigningKey { get; set; } = string.Empty;
        public string EncryptingKey { get; set; } = string.Empty;
        private readonly string TokenexpireInHrs = "1";
        private readonly int TokenExpireinSecs = 3600;
        private readonly int TokenExpireinYrs = 13;
        private readonly AppSetting _appSetting;
        public JWTService(IConfiguration config, AppSetting appSetting)
        {
            _config = config;
            _appSetting = appSetting;
            SigningKey = _appSetting.SigningKey; //_config["JwtSettings:SigningKey"];// "ProEMLh5e_qnzdNUQrqdHPgp";// 
            EncryptingKey = _appSetting.EncryptingKey; //_config["JwtSettings:EncryptingKey"];//"ProEMLh5e_qnzdNU";//
            TokenexpireInHrs = _appSetting.TokenexpireInHrs; //_config["JwtSettings:TokenexpireInHrs"];//"ProEMLh5e_qnzdNU";//
            TokenExpireinSecs = string.IsNullOrEmpty(TokenexpireInHrs) ? TokenExpireinSecs : Convert.ToInt32(TokenexpireInHrs) * 3600;
        }

        public JWTService(string signingKey, string encryptingKey, string tokenexpireInHrs)
        {
            SigningKey = signingKey;// "ProEMLh5e_qnzdNUQrqdHPgp";// 
            EncryptingKey = encryptingKey;//"ProEMLh5e_qnzdNU";//
            TokenexpireInHrs = tokenexpireInHrs;//"ProEMLh5e_qnzdNU";//
            TokenExpireinSecs = string.IsNullOrEmpty(TokenexpireInHrs) ? TokenExpireinSecs : Convert.ToInt32(TokenexpireInHrs) * 3600;
        }
        public JWTService(string signingKey, string encryptingKey, int tokenexpireInYrs)
        {
            SigningKey = signingKey;// "ProEMLh5e_qnzdNUQrqdHPgp";// 
            EncryptingKey = encryptingKey;//"ProEMLh5e_qnzdNU";//
            TokenExpireinYrs = tokenexpireInYrs;
            //TokenexpireInHrs = tokenexpireInHrs;//"ProEMLh5e_qnzdNU";//
            //TokenExpireinSecs = string.IsNullOrEmpty(TokenexpireInHrs) ? TokenExpireinSecs : Convert.ToInt32(TokenexpireInHrs) * 3600;
        }
        public UserValidationResponse GetUserClaims(string token)
        {

            return GetTokenClaims(new UserValidationRequest
            {
                TokenData = token.ToString().Replace("Bearer ", string.Empty)
            });
        }
        public bool IsTokenValid(string token)
        {
            if (string.IsNullOrEmpty(token))
                throw new ArgumentException("Given token is null or empty.");

            TokenValidationParameters tokenValidationParameters = GetTokenValidationParameters();

            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            try
            {
                ClaimsPrincipal tokenValid = jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public JWTResponse GenerateToken(JWTRequest request)
        {
            IJWTModel model = GetJWTContainerModel(request.TokenData);

            var handler = new JwtSecurityTokenHandler();

            var jwtSecurityToken = handler.CreateToken(new SecurityTokenDescriptor
            {
                Expires = DateTime.UtcNow.AddSeconds(request.ExpireSeconds == 0 ? TokenExpireinSecs : request.ExpireSeconds),
                EncryptingCredentials = GetEncryptingCredentials(),
                SigningCredentials = GetSigningCredentials(),
                Subject = new ClaimsIdentity(model.Claims),
                Issuer = "issuer",
                Audience = "Audience"

            });

            string tokenString = handler.WriteToken(jwtSecurityToken);
            return new JWTResponse { TokenString = tokenString };
        }
        public JWTResponse GenerateToken(JWTRequest request, int ExpireYears)
        {
            IJWTModel model = GetJWTContainerModel(request.TokenData);

            var handler = new JwtSecurityTokenHandler();

            var jwtSecurityToken = handler.CreateToken(new SecurityTokenDescriptor
            {
                Expires = DateTime.UtcNow.AddYears(ExpireYears),
                EncryptingCredentials = GetEncryptingCredentials(),
                SigningCredentials = GetSigningCredentials(),
                Subject = new ClaimsIdentity(model.Claims),
                Issuer = "issuer",
                Audience = "Audience"

            });

            string tokenString = handler.WriteToken(jwtSecurityToken);
            return new JWTResponse { TokenString = tokenString };
        }
        public string GenerateJSONWebToken(Users User)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSetting.SecretKey);// _config["JwtSettings:SecretKey"]);
            var TokenexpireInHrs = !string.IsNullOrEmpty(_appSetting.TokenexpireInHrs) ? 1 : Convert.ToDouble(_appSetting.TokenexpireInHrs);
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("UserName", User.UserName.ToString()),
                    new Claim("Email", User.UserEmail),
                    new Claim("Mobile", User.MobileNumber),
                    new Claim("UserID",User.UserID.ToString()),
                    new Claim("role",User.UserTypeID.ToString()),
                   // new Claim("VendorID",User.VendorId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(TokenexpireInHrs),
                Issuer = _appSetting.Issuer,
                Audience = _appSetting.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        public string GenetateTokenWithPrivateKeys(Users User, int expireSeconds)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSetting.SecretKey);// _config["JwtSettings:SecretKey"]);
            var TokenexpireInHrs = expireSeconds != null ? Convert.ToDouble(_appSetting.TokenexpireInHrs) : Convert.ToDouble(expireSeconds);
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                   new Claim("UserName", User.UserName.ToString()),
                   new Claim("Email", User.UserEmail.ToString()),
                    new Claim("Mobile", User.MobileNumber),
                    new Claim("UserID",User.UserID.ToString()),
                   new Claim("role",User.UserTypeID.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(TokenexpireInHrs),
                Issuer = _appSetting.Issuer,
                Audience = _appSetting.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        public UserValidationResponse GetTokenClaims(UserValidationRequest model)
        {
            if (model == null)
            {
                throw new ArgumentNullException("model");
            }

            if (string.IsNullOrEmpty(model.TokenData))
            {
                throw new ArgumentException("Given token is null or empty.");
            }

            TokenValidationParameters tokenValidationParameters = GetTokenValidationParameters();
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            try
            {
                SecurityToken validatedToken;
                ClaimsPrincipal claimsPrincipal = jwtSecurityTokenHandler.ValidateToken(model.TokenData, tokenValidationParameters, out validatedToken);
                return new UserValidationResponse
                {
                    Isvalid = true,
                    TokenExpire = validatedToken.ValidTo,
                    JsonData = (from s in claimsPrincipal.Claims
                                where s.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
                                select s.Value).FirstOrDefault()
                };
            }
            catch (Exception ex)
            {
                return new UserValidationResponse
                {
                    Isvalid = false,
                    TokenExpire = DateTime.Now,
                    JsonData = ex.Message
                };
            }
        }

        public JWTModel GetJWTContainerModel(string name)
        {
            return new JWTModel()
            {
                Claims = new Claim[]
                {
                    new Claim(ClaimTypes.Name, name)
                }
            };
        }


        private TokenValidationParameters GetTokenValidationParameters()
        {
            return new TokenValidationParameters()
            {
                ValidAudiences = new string[] { "Audience" },
                ValidIssuers = new string[] { "issuer" },
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = GetSymmetricSecurityKey(SigningKey),
                // This is the decryption key
                TokenDecryptionKey = GetEncryptSymmetricSecurityKey(EncryptingKey)
            };
        }

        private SigningCredentials GetSigningCredentials()
        {
            return new SigningCredentials(GetSymmetricSecurityKey(SigningKey), SecurityAlgorithms.HmacSha512);
        }

        private EncryptingCredentials GetEncryptingCredentials()
        {
            return new EncryptingCredentials(GetEncryptSymmetricSecurityKey(EncryptingKey),
                SecurityAlgorithms.Aes256KW,
                SecurityAlgorithms.Aes256CbcHmacSha512);
        }

        private SecurityKey GetSymmetricSecurityKey(string SecretKeyValue)
        {
            byte[] symmetricKey = Encoding.Default.GetBytes(SecretKeyValue);
            return new SymmetricSecurityKey(symmetricKey);
        }

        private SecurityKey GetEncryptSymmetricSecurityKey(string SecretKeyValue)
        {
            byte[] _symmetricKey = new byte[32];
            byte[] symmetricKey = Encoding.Default.GetBytes(SecretKeyValue);
            // Note that the ecKey should have 512 / 8 length:
            if (symmetricKey.Length < 32)
            {
                byte[] temparry = new byte[32];
                Array.Copy(symmetricKey, temparry, symmetricKey.Length);
                _symmetricKey = temparry;
            }
            else
            {
                Array.Copy(symmetricKey, _symmetricKey, 32);
            }
            Array.Reverse(_symmetricKey);
            return new SymmetricSecurityKey(_symmetricKey);
        }
    }

    }
