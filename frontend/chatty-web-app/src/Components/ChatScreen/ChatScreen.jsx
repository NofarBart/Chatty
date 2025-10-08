import React, { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import "./ChatScreen.css";
import "../MessageList/MessageList.css";
import MessageList from "../MessageList/MessageList.jsx";
import MessageInput from "../MessageInput/MessageInput.jsx";
import UserList from "../UserList/UserList.jsx";
import * as signalR from "@microsoft/signalr";

const ChatScreen = ({ currUser, targetUser, setTargetUser }) => {
  const [messages, setMessages] = useState([]);
  const [newMessage, setNewMessage] = useState('');
  const [connection, setConnection] = useState(null);
  const [replyToMessage, setReplyToMessage] = useState(null);
  const navigate = useNavigate();


  useEffect(() => {
    const newConnection = new signalR.HubConnectionBuilder()
      .withUrl(`https://localhost:7105/chathub?userId=${currUser.userID}`)
      .withAutomaticReconnect()
      .build();

    setConnection(newConnection);
  }, [currUser.userID]);


  useEffect(() => {
    if (connection) {
      connection.start()
        .then(() => {
          console.log("Connected to SignalR");

          connection.on("ReceiveMessage", message => {
            console.log("Message received from hub:", message);

            if (message.receiverID === currUser.userID || message.senderID === currUser.userID) {
              const formattedMessage = {
                ...message,
                isMe: Number(message.senderID) === Number(currUser.userID),
                timestamp: new Date(message.timestamp).toISOString()
              };
              setMessages(prevMessages => [...prevMessages, formattedMessage]);
            }
          });
        })
        .catch(e => console.error("SignalR Connection failed:", e));
    }
  }, [connection, currUser.userID]);


  useEffect(() => {
    const fetchMessages = async () => {
      setMessages([]);
      if (!targetUser || !currUser) return;

      try {
        const response = await fetch(`https://localhost:7105/messages/cache?targetId=${targetUser.userID}&currentId=${currUser.userID}`);
        if (response.ok) {
          const data = await response.json();
          const formattedData = data.map(msg => ({
            ...msg,
            ParentMessageID: msg.parentMessageID || msg.ParentMessageID || null,
            isMe: Number(msg.senderID) === Number(currUser.userID),
            timestamp: new Date(msg.timestamp).toISOString()
          }));
          setMessages(formattedData);
        } else {
          console.error("Failed to restore old messages");
        }
      } catch (error) {
        console.error("Error fetching old messages:", error);
      }
    };
    fetchMessages();
  }, [currUser, targetUser]);


  const handleNewMessage = async () => {
    if (!newMessage.trim() || !connection) return;
    
    try {
      console.log("Replying to message:", replyToMessage);
      await connection.invoke(
        "SendMessage",
        currUser.userID,
        targetUser.userID,
        newMessage,
        replyToMessage ? replyToMessage.messageID : null
      );
      setNewMessage('');
      setReplyToMessage(null);
    } catch (error) {
      console.error("Error sending message:", error);
    }
  };

  const handleLogout = async () => {
    try {
      if(connection) {
        await connection.stop();
        setConnection(null);
        navigate('/login');
      }
      else {
        console.error("No active connection to stop.");
      }
    }
    catch (error) {
      console.error("Error during logout:", error);
    }
  };

  const handleReply = async (message) => {
    setReplyToMessage(message);
  };

  return (
    <div className="chat-container">
      {/* <button className="report-button" onClick={() => navigate('/reports')}>Reports</button> */}
      {/* <Link to="/reports" className="reports-link">Reports</Link> */}
      <div className="user-list-container">
        <UserList currUser={currUser} setTargetUser={setTargetUser} targetUser={targetUser} />
        <div className="button-footer">
          <button className="report-button" onClick={() => navigate('/reports')}>Reports</button>
          <button className="logout-button" onClick={handleLogout}>Logout</button>
        </div>
      </div>
      <div className="chat-area">
        <header>
          <h1>Chat with: {targetUser ? targetUser.nickname : 'Select a user to chat'}</h1>
        </header>

        {targetUser && (
          <>
            <MessageList messages={messages}
                         handleReply={handleReply}
            />
            {replyToMessage && (
                <div className="reply-preview">
                    Replying to: {replyToMessage.content} 
                    <button onClick={() => setReplyToMessage(null)}>X</button>
                </div>
            )}
            <MessageInput
              className="message-input"
              newMessage={newMessage}
              setNewMessage={setNewMessage}
              handleSendMessage={handleNewMessage}
            />
          </>
        )}
      </div>
    </div>
  );
};

export default ChatScreen;