import { NavLink, Outlet } from "react-router-dom";

const DoctorLayout = () => {
  return (
    <>
      <h2>Doctor Portal</h2>

      <nav style={{ marginBottom: "10px" }}>
        <NavLink to="/appointments">Appointments</NavLink> |{" "}
        <NavLink to="/lab-orders">Lab Orders</NavLink>
      </nav>

      <Outlet />
    </>
  );
};

export default DoctorLayout;
