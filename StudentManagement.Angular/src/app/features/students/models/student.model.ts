export interface Student {
  id: number;
  name: string;
  dateOfBirth: string;
  age: number;
  address: string;
}

export interface CreateStudentRequest {
  name: string;
  dateOfBirth: string;
  address: string;
}
