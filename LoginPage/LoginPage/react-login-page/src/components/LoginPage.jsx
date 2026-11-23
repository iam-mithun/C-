import { useEffect, useState } from "react";
import { getLoginDetails } from "../api/loginApi";

export const LoginPage = () => {

    const [users, setUsers] = useState([]);

    useEffect(() => {
        getLoginDetails().then(data => setUsers(data));
    }, [])

    return (
        <div>
            <h1>Current Users</h1>
            {
                users.map(u => (
                    <div key={u.id}>
                        <p>Email: {u.email}</p>
                        <p>Password: {u.password}</p>
                        <h3>Type: {u.type}</h3>
                    </div>
                ))
            }
        </div>
    )
}