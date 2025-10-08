using ClearMash.Utils.DAL;
using Chatty.Api.Models;
namespace Chatty.Api.Services
{

    public class DalSerivce
    {
        private readonly SqlServerDAL _dal;

        public DalSerivce(string connectionString)
        {
            _dal = new SqlServerDAL(connectionString);
        }

        public SqlServerDAL GetDal()
        {
            return _dal;
        }

        public List<Message> GetCachedMessages(int userAId, int userBId)
        {
            var dal = _dal;
            var messages = dal.ExecCmdWithParamsAndResult<List<Message>>(
                SqlServerDAL.CommandType.StoredProcedure,
                "GetCachedMessages",
                new Dictionary<string, object>
                {
                    { "@UserA", userAId },
                    { "@UserB", userBId }
                },
                (reader) =>
                {
                    if (reader == null) return new List<Message>();
                    var msgs = new List<Message>();
                    while (reader.Read())
                    {
                        var parentIdObj = reader["ParentMessageID"];
                        msgs.Add(new Message
                        {
                            MessageID = reader.GetInt32("MessageID"),
                            SenderID = reader.GetInt32("SenderID"),
                            ReceiverID = reader.GetInt32("ReceiverID"),
                            Content = reader.GetString("Content"),
                            Timestamp = reader.GetDateTime("Timestamp"),
                            ParentMessageID = parentIdObj == DBNull.Value ? (int?)null : (int?)parentIdObj
                        });
                    }
                    return msgs;
                }
            );
            return messages;
        }

        public Message SendMessage(int senderId, int receiverId, string content, int? parentMessageId)
        {
            object parentIdParam = (object?)parentMessageId ?? DBNull.Value;
            var newMessage = _dal.ExecCmdWithParamsAndResult<Message>(
                SqlServerDAL.CommandType.StoredProcedure,
                "SendMessage",
                new Dictionary<string, object>
                {
                    { "@SenderId", senderId },
                    { "@ReceiverId", receiverId },
                    { "@Content", content },
                    { "@ParentMessageID", parentIdParam }
                },
                (reader) =>
                {
                    if (reader == null || !reader.Read())
                    {
                        return null;
                    }

                    var parentIdObj = reader["ParentMessageID"];

                    return new Message
                    {
                        MessageID = reader.GetInt32("MessageID"), // המפתח לתיקון!
                        SenderID = reader.GetInt32("SenderID"),
                        ReceiverID = reader.GetInt32("ReceiverID"),
                        Content = reader.GetString("Content"),
                        Timestamp = reader.GetDateTime("Timestamp"),
                        ParentMessageID = parentIdObj == DBNull.Value ? (int?)null : (int?)parentIdObj
                    };
                }
            );
            return newMessage;
        }

        public List<User> GetUsers()
        {
            var dal = _dal;
            var users = dal.ExecCmdWithParamsAndResult<List<User>>(
                SqlServerDAL.CommandType.StoredProcedure,
                "GetUsers",
                new Dictionary<string, object>(),
                (reader) =>
                {
                    if (reader == null) return new List<User>();
                    var userList = new List<User>();
                    while (reader.Read())
                    {
                        userList.Add(new User
                        {
                            UserID = reader.GetInt32("UserID"),
                            Username = reader.GetString("Username"),
                            Nickname = reader.GetString("Nickname")
                        });
                    }
                    return userList;
                }
            );
            return users;
        }

        public List<HourAverage> GetAverageMessageLengthPerHour()
        {
            var dal = _dal;
            var averages = dal.ExecCmdWithParamsAndResult<List<HourAverage>>(
                SqlServerDAL.CommandType.StoredProcedure,
                "GetAverageMessageLengthPerHour",
                new Dictionary<string, object>(),
                (reader) =>
                {
                    var avgList = new List<HourAverage>();
                    if (reader == null) return avgList;
                    while (reader.Read())
                    {
                        avgList.Add(new HourAverage
                        {
                            Hour = reader.GetInt32("HourOfDay"),
                            AverageMessages = reader.GetDouble("AvgMessageLength")
                        });
                    }
                    return avgList;
                }
            );
            return averages;
        }

        public string SignupUserWithHash(string username, string nickname, string hashedPassword)
        {
            var result = _dal.ExecCmdWithParamsAndResult<string>(
                SqlServerDAL.CommandType.StoredProcedure,
                "SignupUser",
                new Dictionary<string, object>
                {
                    { "@Username", username },
                    { "@Nickname", nickname },
                    { "@Password", hashedPassword }
                },
                (reader) =>
                {
                    if (reader.Read())
                    {
                        return reader.GetString("Result");
                    }
                    return string.Empty;
                }
            );
            return result;
        }

        public LoginDetails GetLoginDetails(string username)
        {
            var details = _dal.ExecCmdWithParamsAndResult<LoginDetails>(
                SqlServerDAL.CommandType.StoredProcedure,
                "GetLoginDetailsForAuth",
                new Dictionary<string, object>
                {
                    { "@Username", username }
                },
                (reader) =>
                {
                    if (reader == null || !reader.Read()) 
                    {
                        return null;
                    }
                    // read LockoutUntil safely (it can be null)
                    var lockoutUntilObj = reader["LockoutUntil"];
                    
                    return new LoginDetails
                    {
                        UserID = reader.GetInt32("UserID"),
                        Username = reader.GetString("Username"),
                        Nickname = reader.GetString("Nickname"),
                        HashedPassword = reader.GetString("HashedPassword"), 
                        FailedLoginAttempts = reader.GetInt32("FailedLoginAttempts"),
                        LockoutUntil = lockoutUntilObj == DBNull.Value ? (DateTime?)null : reader.GetDateTime("LockoutUntil")
                    };
                }
            );
            return details;
        }

        public void UpdateLoginFailure(string username, int failedAttempts, DateTime? lockoutUntil)
        {
            _dal.ExecCmdWithParams(
                SqlServerDAL.CommandType.StoredProcedure,
                "UpdateLoginFailure",
                new Dictionary<string, object>
                {
                    { "@Username", username },
                    { "@FailedLoginAttempts", failedAttempts },
                    { "@LockoutUntil", (object?)lockoutUntil ?? DBNull.Value }
                }
            );
        }
    }

    
}

