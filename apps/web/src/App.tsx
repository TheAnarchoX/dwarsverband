import { Route, Routes } from "react-router-dom";
import { AppShell } from "@/components/layout/AppShell";
import { AboutSafetyPage } from "@/pages/AboutSafetyPage";
import { CampaignsPage } from "@/pages/CampaignsPage";
import { DashboardPage } from "@/pages/DashboardPage";
import { IngestionJobsPage } from "@/pages/IngestionJobsPage";
import { IntelligencePage } from "@/pages/IntelligencePage";
import { MovementsPage } from "@/pages/MovementsPage";
import { ResearchDeskPage } from "@/pages/ResearchDeskPage";
import { ResourcesPage } from "@/pages/ResourcesPage";

export default function App() {
  return (
    <AppShell>
      <Routes>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/movements" element={<MovementsPage />} />
        <Route path="/campaigns" element={<CampaignsPage />} />
        <Route path="/resources" element={<ResourcesPage />} />
        <Route path="/intelligence" element={<IntelligencePage />} />
        <Route path="/research" element={<ResearchDeskPage />} />
        <Route path="/ingestion" element={<IngestionJobsPage />} />
        <Route path="/safety" element={<AboutSafetyPage />} />
      </Routes>
    </AppShell>
  );
}
