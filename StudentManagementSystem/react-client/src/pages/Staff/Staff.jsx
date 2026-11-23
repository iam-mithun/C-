import { useEffect, useState } from "react";
import { getStaffs } from "../../api/staffApi";


export const Staff = () => {

    const [staffs, setStaffs] = useState([]);

    useEffect(() => {
        getStaffs().then(data => setStaffs(data));
    }, [])


    return (
        <div>
            <h1>Staff Details</h1>

            <ul>
                {
                    staffs.map(s => (
                        <li key={s.id}>
                            <h1>
                                Staff Name: {s.name}, 
                                Staff ID: {s.staffId}, 
                                Department: {s.department}, 
                                Salary: {s.salary}
                            </h1>
                        </li>
                    ))
                }
            </ul>
        </div>
    )

}