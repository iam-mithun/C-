import { useState } from "react"
import { updateStudent } from "../services/studentServices";



export const UpdateStudent = () => {

    const [id, setId] = useState("");
    const [form, setForm] = useState({
        name: "",
        email: "",
        phone: "",
        department: ""
    });

    const handleChange = (e) => {
        setForm({...form, [e.target.name] : e.target.value});
    };

    const handleUpdate = async () => {
        await updateStudent(id, form);
        alert("Student Updated Successfully!");
        setId("");
        setForm({
            name: "",
            email: "",
            phone: "",
            department: ""
        });
    };


  return (
    <section className="panel">
        <div className="panel__header">
            <span className="panel__eyebrow">Refine</span>
            <h2>Update Student</h2>
            <p>Adjust an existing record by entering the student ID and new details.</p>
        </div>

        <div className="student-form">
            <label className="field">
                <span>Student ID</span>
                <input placeholder="Enter student ID" value={id} onChange={(e) => setId(e.target.value)} />
            </label>

            <label className="field">
                <span>Full Name</span>
                <input name="name" placeholder="Updated name" value={form.name} onChange={handleChange} />
            </label>

            <label className="field">
                <span>Email Address</span>
                <input name="email" type="email" placeholder="Updated email" value={form.email} onChange={handleChange}/>
            </label>

            <label className="field">
                <span>Phone Number</span>
                <input name="phone" placeholder="Updated phone" value={form.phone} onChange={handleChange} />
            </label>

            <label className="field">
                <span>Department</span>
                <input  name="department" placeholder="Updated department" value={form.department} onChange={handleChange}/>
            </label>

            <button className="button button--secondary" onClick={handleUpdate}>Update Record</button>
        </div>
    </section>
  )
}
