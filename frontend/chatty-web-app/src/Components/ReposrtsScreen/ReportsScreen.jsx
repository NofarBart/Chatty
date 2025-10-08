import React, { useState, useEffect } from 'react'
import { useNavigate } from "react-router-dom";
import "./ReportsScreen.css"

const ReportsScreen = () => {
    const [reports, setReports] = useState([]);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchReports = async () => {
            try {
                const response = await fetch('https://localhost:7105/reports/statistics', { method: 'GET' })
                if (response.ok) {
                    const data = await response.json()
                    setReports(data)
                } else {
                    console.error("Failed to fetch reports")
                }
            } catch (error) {
                console.error("Error fetching reports:", error)
            }
        }
        fetchReports()
    }, [])
  return (
    <div className="reports-wrapper">
        <div className="reports-container">
            <h2 className="reports-title">Average Messages per Hour</h2>
            <table  className="reports-table" border="1" style={{ margin: "0 auto", borderCollapse: "collapse" }}>
                <thead>
                    <tr>
                        <th>Hour</th>
                        <th>Average Messages</th>
                    </tr>
                </thead>
                <tbody>
                    {reports.map((report, index) => (
                        <tr key={index}>
                            <td>{`${report.hour.toString().padStart(2, '0')}:00 - ${(report.hour + 1).toString().padStart(2, '0')}:00`}</td>
                            <td>{report.averageMessages}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
            <div className="button-footer">
                <button className="back-button" onClick={() => navigate('/chat')}>Back to Chat</button>
            </div>
        </div>
    </div>
  )
}

export default ReportsScreen