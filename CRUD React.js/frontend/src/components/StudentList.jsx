import { useEffect, useState } from "react"

import {getStudents, deleteStudent} from "../services/studentServices"


export const StudentList = () => {

    const [students, setStudents] = useState([]);

    const loadStudents = async () => {
        const res = await getStudents();
        setStudents(res.data);
    };

    useEffect(() => {
        loadStudents();
    }, [])

    const handleDelete = async (id) => {
        await deleteStudent(id);
        loadStudents();
    };


  return (
    <section className="panel panel--list">
        <div className="panel__header panel__header--inline">
            <div>
                <span className="panel__eyebrow">Directory</span>
                <h2>Students</h2>
                <p>Your live roster of student records.</p>
            </div>
            <div className="stat-chip">
                <span>Total</span>
                <strong>{students.length}</strong>
            </div>
        </div>

        <div className="student-list">
            {students.length === 0 ? (
                <div className="empty-state">
                    <h3>No students yet</h3>
                    <p>Add your first student to start building the directory.</p>
                </div>
            ) : (
                students.map((s) => (
                    <article className="student-card" key={s.id}>
                        <div className="student-card__avatar">
                            {s.name?.charAt(0)?.toUpperCase() || "S"}
                        </div>
                        <div className="student-card__content">
                            <div className="student-card__top">
                                <h3>{s.name}</h3>
                                <span className="student-card__id">ID #{s.id}</span>
                            </div>
                            <p>{s.email}</p>
                            <div className="student-card__meta">
                                <span>{s.phone || "No phone added"}</span>
                                <span>{s.department || "No department added"}</span>
                            </div>
                        </div>
                        <button className="button button--ghost" onClick={() => handleDelete(s.id)}>
                            Delete
                        </button>
                    </article>
                ))
            )}
        </div>
    </section>
  )
}
