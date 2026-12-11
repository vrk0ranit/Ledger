
using LedgerCommon.DTO;
using LedgerService.Interface;
using LedgerService.DataAccess;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LedgerService.Services
{
    public class UserService : IUser
    {
        private readonly DbConnection _dbConnection;

        public UserService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<Response> CreateUser(UserDTO user)
        {
            try
            {
                using (SqlConnection con = _dbConnection.GetConnection())
                {
                    await con.OpenAsync();

                    string query = @"
                        INSERT INTO TBL_USER_DETAILS
                        (UserName, Age, Address, PhoneNo)
                        VALUES
                        (@UserName, @Age, @Address, @PhoneNo)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlParameter[] parameters =
                        {
                            new SqlParameter("@UserName", SqlDbType.VarChar, 100) { Value = user.UserName },
                            new SqlParameter("@Age", SqlDbType.Int) { Value = (object?)user.Age ?? DBNull.Value },
                            new SqlParameter("@Address", SqlDbType.VarChar, 250) { Value = (object?)user.Address ?? DBNull.Value },
                            new SqlParameter("@PhoneNo", SqlDbType.VarChar, 15) { Value = (object?)user.PhoneNo ?? DBNull.Value }
                        };

                        cmd.Parameters.AddRange(parameters);

                        int result = await cmd.ExecuteNonQueryAsync();

                        if (result > 0)
                        {
                            return new Response
                            {
                                IsSuccess = true,
                                Message = "User created successfully"
                            };
                        }

                        return new Response
                        {
                            IsSuccess = false,
                            Message = "User creation failed"
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new Response
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }


        public async Task<UserDTO> FindUser(int userId)
        {
            try
            {
                using (SqlConnection con = _dbConnection.GetConnection())
                {
                    await con.OpenAsync();

                    string query = @"SELECT UserId, UserName, Age, Address, PhoneNo, CreatedDate
                             FROM TBL_USER_DETAILS
                             WHERE UserId = @UserId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlParameter[] parameters =
                        {
                    new SqlParameter("@UserId", SqlDbType.BigInt) { Value = userId }
                };

                        cmd.Parameters.AddRange(parameters);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserDTO
                                {
                                    UserId = Convert.ToInt64(reader["UserId"]),
                                    UserName = reader["UserName"].ToString(),
                                    Age = reader["Age"] == DBNull.Value ? null : Convert.ToInt32(reader["Age"]),
                                    Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                                    PhoneNo = reader["PhoneNo"] == DBNull.Value ? null : reader["PhoneNo"].ToString(),
                                    CreatedDate = reader["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreatedDate"])
                                };
                            }

                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }



        public async Task<List<UserDTO>> GetAllUser()
        {
            List<UserDTO> users = new List<UserDTO>();

            try
            {
                using (SqlConnection con = _dbConnection.GetConnection())
                {
                    await con.OpenAsync();

                    string query = @"SELECT UserId, UserName, Age, Address, PhoneNo, CreatedDate
                             FROM TBL_USER_DETAILS";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                UserDTO user = new UserDTO
                                {
                                    UserId = Convert.ToInt64(reader["UserId"]),
                                    UserName = reader["UserName"].ToString(),
                                    Age = reader["Age"] == DBNull.Value ? null : Convert.ToInt32(reader["Age"]),
                                    Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                                    PhoneNo = reader["PhoneNo"] == DBNull.Value ? null : reader["PhoneNo"].ToString(),
                                    CreatedDate = reader["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreatedDate"])
                                };

                                users.Add(user);
                            }
                        }
                    }
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
