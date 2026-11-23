import { useEffect, useState } from "react";
import { getSchools } from "../../api/schoolApi";

const School = () => {

    const [schools, setSchools] = useState([]);

    useEffect(() => {
        getSchools().then(data => setSchools(data));
    }, []);

    return (
        <div>
            <h1>Schools List</h1>
            <ul>
                {
                    schools.map(s => (
                        <li key={s.id}>
                            <h1>
                                School ID: {s.schoolId}, 
                                Name: {s.name}, 
                                Board: {s.board}, 
                                Address: {s.address}
                            </h1>
                        </li>
                    ))
                }
            </ul>
                
            

        </div>
    )
}

export default School;