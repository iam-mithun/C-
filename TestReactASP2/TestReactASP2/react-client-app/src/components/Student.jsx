import React, { useEffect, useState } from "react";

const Student = () => {
  const [student, setStudent] = useState([]);

  useEffect(() => {
    fetch("/api/studentapi")
      .then((res) => res.json())
      .then((data) => setStudent(data));
  }, []);

  return (
    <div>
      <h1>Student Details</h1>
      <ul>
        {student.map((s) => (
          <li key={s.studentId}>
            {s.studentName} - {s.department}
          </li>
        ))}
      </ul>
    </div>
  );
};

export default Student;
