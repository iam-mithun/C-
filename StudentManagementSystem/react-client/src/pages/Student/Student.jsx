import { useEffect, useState } from "react"
import { getStudents } from "../../api/studentApi"

export const Student = () => {

    const [students, setStudents] = useState([]);

    useEffect(() => {
        getStudents().then(data => setStudents(data));
    }, []);

    return (
        <div>
            <h1>Student Details</h1>
            <ul>
                {
                    students.map(s => (
                        <li key={s.id}>
                            <h1>
                                Student Name: {s.name}, &nbsp;
                                Register No: {s.regNo}, &nbsp;
                                Department: {s.department}, &nbsp;
                                Year: {s.year}
                            </h1>
                        </li>
                    ))
                }
            </ul>

        </div>
    )
}