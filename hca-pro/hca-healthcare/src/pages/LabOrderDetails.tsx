import { useParams } from "react-router-dom";

const LabOrderDetails = () => {
  const { id } = useParams();
  return <h3>Lab Order Details for ID: {id}</h3>;
};

export default LabOrderDetails;

