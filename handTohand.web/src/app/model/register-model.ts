export class UserRegisterModel {
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  mobileNumber: string;
  address: string;
  password: string;
  confirmPassword: string;


}
export class UserLoginModel {
  username: string; 
  password: string;


}
export class changepasswordModel {

  email: string;
  newPassword: string;
  confirmPassword: string;
  code: string;
}

export class UserToken {
  sub: string;          // admin Id
  unique_name: string;  // full name
  role: string;         // role
  exp?: number;         // optional: expiry
  given_name: string//role
}
