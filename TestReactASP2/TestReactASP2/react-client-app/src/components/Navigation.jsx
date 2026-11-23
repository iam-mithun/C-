import React from 'react'
import { Link } from 'react-router-dom'

const Navigation = () => {
  return (
    <div>
        <h1>College Navigation</h1>

        <Link to="/college">College</Link>
        <Link to="/student">Student</Link>  

    </div>
  )
}

export default Navigation