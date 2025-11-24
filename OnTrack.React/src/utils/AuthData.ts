export default class AuthData {
    constructor(public refreshToken: string, public accessToken: string, public username: string) { }

    public static loadData(): AuthData | null {
        const storedData = localStorage.getItem("auth_data");

        if (storedData) {
            return JSON.parse(storedData) as AuthData;
        } else {
            return null;
        }
    }

    public static saveData(data: AuthData | null) {
        if (data === null) {
            localStorage.removeItem("auth_data");
        } else {
            localStorage.setItem("auth_data", JSON.stringify(data));
        }
    }

}
