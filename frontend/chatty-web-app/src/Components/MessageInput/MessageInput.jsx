import react from "react";
import "../ChatScreen/ChatScreen.css";
import "./MessageInput.css";

const MessageInput = ({ newMessage, setNewMessage, handleSendMessage }) => {
    const handleSubmit = (e) => {
        e.preventDefault();
        handleSendMessage();
    };
    return (
        <form className="message-input" onSubmit={handleSubmit}>
            <input className=""
                type="text"
                value={newMessage} 
                onChange={(e) => setNewMessage(e.target.value)}
                placeholder="Type your message..."
                required
            />
            <button type="submit">Send</button>
        </form>
    );
}

export default MessageInput;