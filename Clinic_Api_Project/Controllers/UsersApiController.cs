using Azure.Core;
using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Clinic_Api_Project.Controllers
{

    [Authorize(Roles = "Admin")]
    [Authorize]
    [Route("api/Users")]
    [ApiController]
    public class UsersApiController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllUsers")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<UserViewAllDto>> GetAllUsers()
        {

            List<UserViewAllDto> UserViewAll = Clinic_BuisnessLayer.clsUsers.GetAllUsers();
            if (UserViewAll.Count == 0)
            {
                return NotFound("No User Found!");
            }
            return Ok(UserViewAll);
        }


        [HttpPost(Name = "AddUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<UserDto> AddNewUser(clsUsersRequestDto userDto)
        {

            Clinic_BuisnessLayer.clsUsers User = new Clinic_BuisnessLayer.clsUsers(new UserDto(0, userDto.UserName
                , userDto.Password, userDto.Permissions, 0,userDto.Role,null,DateTime.MinValue,DateTime.MinValue,
               userDto.NationalNo, userDto.FirstName, userDto.SecondName, userDto.ThirdName,
               userDto.LastName, userDto.DateOfBirth, userDto.Gendor, userDto.Address, userDto.Phone,
               userDto.Email, userDto.NationalityCountryID, userDto.ImagePath));

            if (!User.Save())
            {
                return BadRequest("Invalid user data.");
            }
            UserDto userDto1 = new UserDto(User.UserID, userDto.UserName
                , User.PasswordHash, userDto.Permissions, User.PersonID,userDto.Role, null, DateTime.MinValue, DateTime.MinValue,
               userDto.NationalNo, userDto.FirstName, userDto.SecondName, userDto.ThirdName,
               userDto.LastName, userDto.DateOfBirth, userDto.Gendor, userDto.Address, userDto.Phone,
               userDto.Email, userDto.NationalityCountryID, userDto.ImagePath);


            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetUserById", new { id = userDto1.UserID }, userDto1);

        }


        [HttpGet("{id:int}", Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> GetUserById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsUsers clsUser = Clinic_BuisnessLayer.clsUsers.Find(id);

            if (clsUser == null)
            {
                return NotFound($"User with ID {id} not found.");
            }
            //here we get only the DTO object to send it back.

            UserDto UDTO = clsUser.UDTO;

            return Ok(UDTO);
        }


        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> UpdateUser(int id, UserDto userDto)
        {
            if (userDto == null || id <= 0 || string.IsNullOrEmpty(userDto.NationalNo) || string.IsNullOrEmpty(userDto.FirstName)
                || string.IsNullOrEmpty(userDto.LastName) || string.IsNullOrEmpty(userDto.Email)
                || userDto.NationalityCountryID <= 0 || string.IsNullOrEmpty(userDto.UserName) || string.IsNullOrEmpty(userDto.Role) ||
                string.IsNullOrEmpty(userDto.PasswordHash))
            {
                return BadRequest("Invalid User data.");
            }


            Clinic_BuisnessLayer.clsUsers clsUsers = Clinic_BuisnessLayer.clsUsers.Find(id);


            if (clsUsers == null)
            {
                return NotFound($"Users with ID {id} not found.");
            }

         //   bool isValidPassword = BCrypt.Net.BCrypt.Verify(clsUsers.PasswordHash, userDto.PasswordHash);
        //    if (!isValidPassword)
         //       clsUsers.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.PasswordHash);


            clsUsers.UserID = userDto.UserID;
            clsUsers.UserName = userDto.UserName;
            clsUsers.PasswordHash = userDto.PasswordHash;
            clsUsers.Permissions = userDto.Permissions;
            clsUsers.PersonID = userDto.PersonID;
            clsUsers.Role = userDto.Role;
            clsUsers.RefreshTokenHash = userDto.RefreshTokenHash;
            clsUsers.RefreshTokenExpiresAt=userDto.RefreshTokenExpiresAt;
            clsUsers.RefreshTokenRevokedAt = userDto.RefreshTokenRevokedAt;

            clsUsers.NationalNo = userDto.NationalNo;
            clsUsers.FirstName = userDto.FirstName;
            clsUsers.ThirdName = userDto.ThirdName;
            clsUsers.SecondName = userDto.SecondName;
            clsUsers.LastName = userDto.LastName;
            clsUsers.Address = userDto.Address;
            clsUsers.Phone = userDto.Phone;
            clsUsers._ImagePath = userDto.ImagePath;
            clsUsers.NationalityCountryID = userDto.NationalityCountryID;
            clsUsers.PersonID = userDto.PersonID;
            clsUsers.DateOfBirth = userDto.DateOfBirth;
            clsUsers.Gendor = userDto.Gendor;



            if (!clsUsers.Save())
                return BadRequest("Invalid User data........");
            else
                return Ok(clsUsers.UDTO);

        }

        //here we use HttpDelete method
        [HttpDelete("{id}", Name = "DeleteUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteUser(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsUsers clsUsers = Clinic_BuisnessLayer.clsUsers.Find(id);


            if (clsUsers == null)
            {
                return NotFound($"Users with ID {id} not found.");
            }

            if (clsUsers.DeleteUser())

                return Ok($"User with ID {id} has been deleted.");
            else
                return NotFound($"User with ID {id} not found. no rows deleted!");
        }

        [HttpGet("{UserName}", Name = "IsUserExistByID")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<UserDto> IsUserExistByUserName(string UserName)
        {

            if (string.IsNullOrEmpty(UserName))
            {
                return BadRequest($"Not accepted User Name {UserName}");
            }

            bool IsActive = Clinic_BuisnessLayer.clsUsers.IsUserExisteByUserName(UserName);

            return Ok(IsActive);
        }

    }
}
