import { useParams } from "react-router-dom";

const AppointmentDetails = () => {
  const { id } = useParams();
  return <h3>Appointment Details for ID: {id}</h3>;
};

export default AppointmentDetails;


