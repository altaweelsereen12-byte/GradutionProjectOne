

export class loginModel {

  Username:string

  PasswordHash:string
}
export class UserToken {
  sub: string;          // admin Id
  unique_name: string;  // full name
  role: string;         // role
  exp?: number;         // optional: expiry
  given_name: string//role
}
