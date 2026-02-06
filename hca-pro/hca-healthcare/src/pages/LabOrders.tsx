import { useNavigate } from "react-router-dom";

const LabOrders = () => {
  const navigate = useNavigate();

  return (
    <>
      <h3>Lab Orders</h3>
      <button onClick={() => navigate("/lab-orders/9001")}>
        View Lab Order 9001
      </button>
    </>
  );
};

export default LabOrders;
