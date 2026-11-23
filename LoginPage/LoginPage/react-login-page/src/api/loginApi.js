export const getLoginDetails = async() => {
    const res = await fetch("/api/loginapi");
    return res.json();
}