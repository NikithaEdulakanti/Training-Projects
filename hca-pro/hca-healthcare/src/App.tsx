import { Routes, Route } from "react-router-dom";
import ProtectedRoute from "./components/ProtectedRoute";
import DoctorLayout from "./layouts/DoctorLayout";
import Appointments from "./pages/Appointments";
import AppointmentDetails from "./pages/AppointmentDetails";
import LabOrders from "./pages/LabOrders";
import LabOrderDetails from "./pages/LabOrderDetails";
import PatientList from "./components/PatientList";

function App() {
  return (
    <Routes>
      <Route
        element={
          <ProtectedRoute>
            <DoctorLayout />
          </ProtectedRoute>
        }
      >
        <Route path="/appointments" element={<Appointments />} />
        <Route path="/appointments/:id" element={<AppointmentDetails />} />
        <Route path="/lab-orders" element={<LabOrders />} />
        <Route path="/lab-orders/:id" element={<LabOrderDetails />} />
        <Route path="/patients" element={<PatientList />} />
      </Route>
    </Routes>
  );
}

export default App;

