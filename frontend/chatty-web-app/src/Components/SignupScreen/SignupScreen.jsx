import React, { useState } from 'react';
import "./SignupScreen.css";

const SignupScreen = () => {
    // State variables to hold the form data
    const [username, setUsername] = useState('');
    const [nickname, setNickname] = useState('');
    const [password, setPassword] = useState('');
    const [message, setMessage] = useState(''); // To display success or error messages

    const handleSubmit = async (e) => {
        e.preventDefault(); // Prevents the default form submission behavior

        // Check if all fields are filled
        if (!username || !nickname || !password) {
            setMessage('All fields are required.');
            return;
        }

        try {
            // Construct the URL with query parameters
            const response = await fetch(`https://localhost:7105/user/signup`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ username, nickname, password })
            });

            if (response.ok) {
                setMessage('User signed up successfully!');
                // Clear the form fields after successful submission
                setUsername('');
                setNickname('');
                setPassword('');
            } else {
                const errorData = await response.text();
                setMessage(`Error: ${errorData}`);
            }
        } catch (error) {
            setMessage(`Network error: ${error.message}`);
        }
    };

    return (
        <div className="form-container">
            <h2>Sign Up</h2>
            <form onSubmit={handleSubmit}>
                <div className="form-group">
                    <label htmlFor="username">Username:</label>
                    <input
                        type="text"
                        id="username"
                        value={username}
                        onChange={(e) => setUsername(e.target.value)}
                    />
                </div>
                <div className="form-group">
                    <label htmlFor="nickname">Nickname:</label>
                    <input
                        type="text"
                        id="nickname"
                        value={nickname}
                        onChange={(e) => setNickname(e.target.value)}
                    />
                </div>
                <div className="form-group">
                    <label htmlFor="password">Password:</label>
                    <input
                        type="password"
                        id="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                    />
                </div>
                <div className="button-container">
                    <button type="submit">Sign Up</button>
                </div>
            </form>
            {message && <p className="message">{message}</p>}
        </div>
    );
};

export default SignupScreen;
