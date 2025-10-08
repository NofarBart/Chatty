import react, {useEffect, useRef} from "react";
import "../ChatScreen/ChatScreen.css";
import "./MessageList.css";

const MessageList = ({ messages, handleReply }) => {
    const messagesEndRef = useRef(null);

    const scrollToBottom = () => {
        messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
    };

    useEffect(() => {
        scrollToBottom();
    }, [messages]);

    const getParentMessage = (parentId) => {
        return messages.find(msg => msg.messageID === parentId);
    };
    return (
        <div className="message-list">
            {messages.map(msg => {
                // check if MessageID exists and is not zero
                const uniqueKey = msg.messageID && msg.messageID !== 0 
                    ? msg.messageID 
                    : `${msg.senderID}-${msg.content}-${Math.random()}`;
                const parentMessage = msg.parentMessageID 
                    ? getParentMessage(msg.parentMessageID) 
                    : null;
                return (
                    <div 
                        key={uniqueKey}
                        className={`message-bubble ${msg.isMe ? 'me' : 'other'}`}>
                        {parentMessage && (
                            <div className="reply-context">
                                <span className="reply-label">
                                    Message reply to {parentMessage.isMe ? "you" : "them"}:
                                </span>
                                <p className="reply-content">
                                    {/* presenting a part of original message */}
                                    {parentMessage.content.substring(0, 30)}
                                </p>
                            </div>
                        )}
                        <span className="message-content">{msg.content}</span>
                        <div className="message-footer">
                            <span className="message-time">{new Date(msg.timestamp).toLocaleTimeString('he-IL', { hour: '2-digit', minute: '2-digit' })}</span>
                            <button className="reply-button" onClick={() => handleReply(msg)}>Reply</button>
                        </div>
                    </div>
                );
            })}
            <div ref={messagesEndRef} />
        </div>
    );
}

export default MessageList;