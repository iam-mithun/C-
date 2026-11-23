export const getStudents = async() => {
    const res = await fetch("/api/studentapi");
    return res.json();
};