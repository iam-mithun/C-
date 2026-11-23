import { Routes, Route } from "react-router-dom";
import "./App.css";
import College from "./components/College";
import Student from "./components/Student";
import Navigation from "./components/Navigation";

function App() {
  return (
    <Routes>
      <Route path="/" element={<Navigation/>}/>
      <Route path="/college" element={<College/>} />
      <Route path="/student" element={<Student/>} />
    </Routes>
  );
}

export default App;
