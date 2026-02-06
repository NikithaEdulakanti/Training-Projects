import { useAppointmentsQuery } from "../hooks/useAppointmentsQuery";
import { useCreateAppointment } from "../hooks/useCreateAppointment";

const Appointments = () => {
  const { data } = useAppointmentsQuery();
  const createAppointment = useCreateAppointment();

  const handleAddAppointment = () => {
    createAppointment.mutate({
      id: Date.now(),
      patientName: "New Patient",
    });
  };

  return (
    <>
      <h3>Appointments</h3>

      <button onClick={handleAddAppointment}>
        + Create Appointment
      </button>

      <ul>
        {data?.map((a) => (
          <li key={a.id}>{a.patientName}</li>
        ))}
      </ul>
    </>
  );
};

export default Appointments;
