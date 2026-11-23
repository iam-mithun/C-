import { useState } from "react"
import { addStudent } from "../services/studentServices";



export const AddStudent = () => {

    const [form, setForm] = useState({
        name: "",
        email: "",
        phone: "",
        department: ""
    });

    const handleChange = (e) => {
        setForm({...form, [e.target.name] : e.target.value});
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        await addStudent(form);
        alert("Student Added Successfully!");
        setForm({
            name: "",
            email: "",
            phone: "",
            department: ""
        });
    }

  return (
    <section className="panel panel--accent">
        <div className="panel__header">
            <span className="panel__eyebrow">Create</span>
            <h2>Add New Student</h2>
            <p>Capture a fresh student profile with a clean, structured form.</p>
        </div>

        <form className="student-form" onSubmit={handleSubmit}>
            <label className="field">
                <span>Full Name</span>
                <input type="text" name="name" placeholder="Aarav Sharma" value={form.name} onChange={handleChange}/>
            </label>

            <label className="field">
                <span>Email Address</span>
                <input type="email" name="email" placeholder="aarav@example.com" value={form.email} onChange={handleChange}/>
            </label>

            <label className="field">
                <span>Phone Number</span>
                <input type="text" name="phone" placeholder="+91 98765 43210" value={form.phone} onChange={handleChange}/>
            </label>

            <label className="field">
                <span>Department</span>
                <input type="text" name="department" placeholder="Computer Science" value={form.department} onChange={handleChange}/>
            </label>

            <button className="button button--primary" type="submit">Add Student</button>
        </form>
    </section>
  )
}
