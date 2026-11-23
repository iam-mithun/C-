export const getStaffs = async() => {
    const res = await fetch("/api/staffapi");
    return res.json();
};