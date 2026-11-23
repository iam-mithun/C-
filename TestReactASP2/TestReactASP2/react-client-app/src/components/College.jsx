import React, { useEffect, useState } from "react";

const College = () => {
  const [college, setCollege] = useState([]);

  useEffect(() => {
    fetch("/api/collegeapi")
      .then((res) => res.json())
      .then((data) => setCollege(data));
  }, []);

  return (
    <div>
      <h1>Collge Details</h1>
      <ul>
        {college.map((c) => (
          <li key={c.collegeId}>
            {c.collegeName} - {c.collegeLocation}
          </li>
        ))}
      </ul>
    </div>
  );
};  

export default College;
