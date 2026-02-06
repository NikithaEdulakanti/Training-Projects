export type Patient = {
  id: number;
  name: string;
  age: number;
};

export const fetchPatients = async (): Promise<Patient[]> => {
  return [
    { id: 1, name: "John Doe", age: 45 },
    { id: 2, name: "Jane Smith", age: 38 },
  ];
};
