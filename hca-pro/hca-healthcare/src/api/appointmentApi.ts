export type Appointment = {
  id: number;
  patientName: string;
};

export const createAppointment = async (
  appointment: Appointment
): Promise<Appointment> => {
  // Simulate network delay
  await new Promise((res) => setTimeout(res, 1000));

  // Simulate backend success
  return appointment;
};
