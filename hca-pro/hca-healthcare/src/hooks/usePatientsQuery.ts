import { useQuery } from "@tanstack/react-query";
import { fetchPatients } from "../api/patientApi";

export const usePatientsQuery = () => {
  return useQuery({
    queryKey: ["patients"],
    queryFn: fetchPatients,
  });
};
