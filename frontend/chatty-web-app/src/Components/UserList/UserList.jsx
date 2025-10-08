import react from "react";
import "./UserList.css";

// gets users and onSelectUser as props
const UserList = ({ currUser, setTargetUser, targetUser }) => {
    const [users, setUsers] = react.useState([]);

    react.useEffect(() => {
        const fetchUsers = async () => {
            try {
                const response = await fetch('https://localhost:7105/user/list', { method: 'GET' });
                if (response.ok) {
                    const data = await response.json();
                    // Exclude the current user from the list
                    const filteredData = data.filter(user => user.userID !== currUser.userID);
                    setUsers(filteredData);
                }
                else {
                    console.error("Failed to fetch users");
                }
            }
            catch (error) {
                console.error("Error fetching users:", error);
            }
        }
        fetchUsers();
    }, [currUser.UserID]);

    const handleSelectUser = (user) => {
        console.log(user)
        setTargetUser(user);
    }

    return (
        <div className="user-list">
            <h3 className="list-title">Users</h3> 
            {users.map(user => (
                <div key={user.userID} className={`user-item ${targetUser && targetUser.userID === user.userID ? 'active' : ''}`}
                    onClick={() => handleSelectUser(user)}>
                    {user.username || user.nickname}   
                </div>
            ))}
        </div>
    );
}

export default UserList;