import React, { useState, useEffect } from 'react';
import { BrowserRouter as Router, Routes, Route, Link, Navigate } from 'react-router-dom';
import SignupScreen from './Components/SignupScreen/SignupScreen.jsx';
import LoginScreen from './Components/LoginScreen/LoginScreen.jsx';
import ChatScreen from './Components/ChatScreen/ChatScreen.jsx';
import ReportsScreen from './Components/ReposrtsScreen/ReportsScreen.jsx';
import './Styles/App.css';

function App() {
  const [currUser, setCurrUser] = useState(null);
  const [targetUser, setTargetUser] = useState(null);
  const isLoggedIn = !!currUser; // Determine if user is logged in based on currUser state

  return (
    <Router>
      <div className="App">
        <header className="App-header">
          <Routes>
            <Route path="/signup" element={<div className="centered-content"><SignupScreen/><Link className="link" to="/login">Already have an account?</Link></div> } />
            <Route path="/login" element={<div className="centered-content"><LoginScreen setCurrUser= {setCurrUser} /><Link className="link" to="/signup">I need to sign up!</Link></div>} />
            <Route path="/chat" element={isLoggedIn ? <ChatScreen 
                                        currUser={currUser} 
                                        targetUser={targetUser}
                                        setTargetUser={setTargetUser}/> : <Navigate to="/login" />} />
            <Route path="/reports" element={<ReportsScreen />} />
            <Route path="/" element={isLoggedIn ? <Navigate to="/chat" /> : <Navigate to="/login" />} />
          </Routes>
        </header>
      </div>
    </Router>
  );
}

export default App;