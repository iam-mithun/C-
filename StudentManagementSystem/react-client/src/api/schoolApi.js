export const getSchools = async() => {
    const res = await fetch("/api/schoolapi");
    return res.json();
};