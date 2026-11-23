import { useEffect, useState } from "react";

function App() {

    const [citizens, setCitizens] = useState([]);
    const [name, setName] = useState("");
    const [age, setAge] = useState("");

    const addCitizen = async () => {

        const citizen = {
            name: name,
            age: parseInt(age)
        };

        await fetch("/api/citizenapi", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(citizen)
        });
    }



    useEffect(() => {
        fetch("/api/citizenapi")
            .then(res => res.json())
            .then(data => setCitizens(data));
    }, []);

    


    return (
        <div>
            <h1>Citizen List</h1>
            <ul>
                {citizens.map(c => (
                    <li key={c.id}>{c.name} - {c.age}</li>
                ))}
            </ul>

            <input 
            placeholder="Enter Name"
            value={name}
            onChange={(e) => setName(e.target.value)}
            />
                
            <input
            placeholder="Enter Age"
            value={age}
            onChange={(e) => setAge(e.target.value)}
            />    

            <button onClick={addCitizen}>Add Citizen</button>
            
        </div>
    );
}

export default App;