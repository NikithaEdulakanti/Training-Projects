import { useMutation, useQueryClient } from "@tanstack/react-query";
import { createAppointment,type Appointment } from "../api/appointmentApi";

export const useCreateAppointment = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: createAppointment,

    // Optimistic Update
    onMutate: async (newAppointment: Appointment) => {
      await queryClient.cancelQueries({ queryKey: ["appointments"] });

      const previousAppointments =
        queryClient.getQueryData<Appointment[]>(["appointments"]);

      queryClient.setQueryData<Appointment[]>(["appointments"], (old) => [
        ...(old || []),
        newAppointment,
      ]);

      return { previousAppointments };
    },

    // Rollback on error
    onError: (_err, _newAppointment, context) => {
      queryClient.setQueryData(
        ["appointments"],
        context?.previousAppointments
      );
    },

    // Refetch after success
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["appointments"] });
    },

    // Automatic retries (default = 3)
    retry: 2,
  });
};
