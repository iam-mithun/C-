import React, { useState, useEffect } from "react";

const Form = () => {
  const [students, setStudents] = useState([]);

  const [name, setName] = useState("");
  const [regNo, setRegNo] = useState("");
  const [department, setDepartment] = useState("");
  const [year, setYear] = useState("");

  const [addSection, setAddSection] = useState("none");
  const [removeSection, setRemoveSection] = useState("none");

  useEffect(() => {
    fetch("/api/studentapi")
      .then((res) => res.json())
      .then((data) => setStudents(data));
  }, []);

  const toggleAddSection = () => {
    addSection == "none" ? setAddSection("block") : setAddSection("none");
  };

  const toggleRemoveSection = () => {
    removeSection == "none" ? setRemoveSection("block") : setRemoveSection("none");
  }

  const toggleUpdateSection = () => {

  }

  const studentData = async () => {
    const student = {
      name: name,
      regNo: Number(regNo),
      department: department,
      year: year,
    };

    await fetch("/api/studentapi", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(student),
    });
  };


  return (
    <div>
      <h1>Student Data</h1>
      <div className="table">
        <table
          border={1}
          cellPadding={5}
          cellSpacing={500}
          style={{
            borderCollapse: "collapse",
          }}
        >
          <thead>
            <tr>
              <th>Student ID</th>
              <th>Student Name</th>
              <th>Register No</th>
              <th>Department</th>
              <th>Year</th>
            </tr>
          </thead>
          <tbody>
            {students.map((s) => (
              <tr key={s.studentID}>
                <td>{s.studentID}</td>
                <td>{s.name}</td>
                <td>{s.regNo}</td>
                <td>{s.department}</td>
                <td>{s.year}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <br />

      <button onClick={toggleAddSection}>Add</button>
      <button onClick={toggleRemoveSection}>Remove</button>
      <button onClick={toggleUpdateSection}>Update</button>

      <div
        className="add"
        style={{
          display: addSection,
        }}
      >
        <label>Name: </label>
        <input
          value={name}
          onChange={(e) => setName(e.target.value)}
          type="text"
        />
        <br />

        <label>Register No: </label>
        <input
          value={regNo}
          onChange={(e) => setRegNo(e.target.value)}
          type="number"
        />
        <br />

        <label>Department: </label>
        <input
          value={department}
          onChange={(e) => setDepartment(e.target.value)}
          type="text"
        />
        <br />

        <label>Year: </label>
        <input
          value={year}
          onChange={(e) => setYear(e.target.value)}
          type="number"
        />
        <br />

        <button type="submit" onClick={studentData}>
          Submit
        </button>
      </div>
      <div className="remove"
           style={{
            display: removeSection
           }}>
          <label>Enter the register no to Delete: </label>
          <input type="text" />
      </div>
    </div>
  );
};

export default Form;
