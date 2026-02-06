import { useQuery } from "@tanstack/react-query";
import { type Appointment } from "../api/appointmentApi";

const fetchAppointments = async (): Promise<Appointment[]> => {
  return [
    { id: 1, patientName: "John Doe" },
    { id: 2, patientName: "Jane Smith" },
  ];
};

export const useAppointmentsQuery = () => {
  return useQuery({
    queryKey: ["appointments"],
    queryFn: fetchAppointments,
    staleTime: 5000,
  });
};




