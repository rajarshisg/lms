export enum UserRole {
    Learner = 0,
    Admin = 1,
}

export interface User {
    id: string;
    name: string;
    email: string;
    role: UserRole;
    createdAt: string;
    updatedAt: string;
}

