import {AddStudent} from "./components/AddStudent"
import { StudentList } from "./components/StudentList"
import { UpdateStudent } from "./components/UpdateStudent"

import './App.css'

function App() {

  return (
    <main className="app-shell">
      <section className="hero">
        <div className="hero__badge">Academic Dashboard</div>
        <h1>Student Management Portal</h1>
        <p>
          Organize records, update profiles, and manage your student directory
          from one calm, polished workspace.
        </p>
      </section>

      <section className="dashboard-grid">
        <div className="dashboard-grid__forms">
          <AddStudent />
          <UpdateStudent />
        </div>
        <StudentList />
      </section>
    </main>
  )
}

export default App
