import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import "./LoginScreen.css";

const LoginScreen = ({ setCurrUser }) => {
    // State variables for form inputs and messages
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const [message, setMessage] = useState('');
    
    // Hook to programmatically navigate to different routes
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault(); // Prevents default form submission

        // Basic validation
        if (!username || !password) {
            setMessage('Please enter both username and password.');
            return;
        }

        try {
            // Send a POST request to your backend API for login
            const response = await fetch(`https://localhost:7105/user/login`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                // The body is sent as a query string in your backend
                // so we can use a query string here to match
                body: JSON.stringify({ username, password })
            });

            if (response.ok) {
                // If the login is successful (HTTP 200 OK), get the user data
                const userData = await response.json();
                
                // Set the login state to true in the parent component (App.js)
                setCurrUser(userData);
                
                // Store the user data for future use (e.g., in a chat component)
                // You can save this to a state variable or to local storage
                localStorage.setItem('currentUser', JSON.stringify(userData));
                
                // Navigate to the chat screen
                navigate('/chat');
            } else {
                // If login fails, get the error message from the backend
                const errorText = await response.text();
                setMessage(`Login failed: ${errorText}`);
            }
        } catch (error) {
            // Catch network or other unexpected errors
            setMessage(`Couldn't login: user doesn't exist or network error.`);
        }
    };

    return (
        <div className="form-container">
            <h2>Login</h2>
            <form onSubmit={handleSubmit}>
                <div className="form-group">
                    <label htmlFor="username">Username:</label>
                    <input
                        type="text"
                        id="username"
                        value={username}
                        onChange={(e) => setUsername(e.target.value)}
                        required
                    />
                </div>
                <div className="form-group">
                    <label htmlFor="password">Password:</label>
                    <input
                        type="password"
                        id="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        required
                    />
                </div>
                <div className="button-container">
                    <button type="submit">Log In</button>
                </div>
            </form>
            {message && <p className="message">{message}</p>}
        </div>
    );
};

export default LoginScreen;