import axios from "axios";

const BASE_URL = "https://localhost:7212/api/Students";

export const getStudents = () => axios.get(BASE_URL);

export const getStudentById = (id) => axios.get(`${BASE_URL}/${id}`);

export const addStudent = (data) => axios.post(BASE_URL, data);

export const updateStudent = (id, data) => axios.put(`${BASE_URL}/${id}`, data);

export const deleteStudent = (id) => axios.delete(`${BASE_URL}/${id}`);                                                 