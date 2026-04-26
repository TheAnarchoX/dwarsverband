import { useQuery } from "@tanstack/react-query";
import { Activity, Archive, BookOpen, DatabaseZap, FileSearch, GitFork, Landmark } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { api } from "@/lib/api";
import { formatDate, LoadingRows, PageHeader, StatusBadge } from "@/pages/page-utils";

export function DashboardPage() {
  const movements = useQuery({ queryKey: ["movements"], queryFn: api.movements });
  const campaigns = useQuery({ queryKey: ["campaigns"], queryFn: api.campaigns });
  const resources = useQuery({ queryKey: ["resources"], queryFn: api.resources });
  const entities = useQuery({ queryKey: ["entities"], queryFn: api.entities });
  const research = useQuery({ queryKey: ["research-requests"], queryFn: api.researchRequests });
  const jobs = useQuery({ queryKey: ["ingestion-jobs"], queryFn: api.ingestionJobs });

  const stats = [
    { label: "Movements", value: movements.data?.length, icon: Landmark },
    { label: "Campaigns", value: campaigns.data?.length, icon: Archive },
    { label: "Resources", value: resources.data?.length, icon: BookOpen },
    { label: "Entities", value: entities.data?.length, icon: GitFork },
    { label: "Research Requests", value: research.data?.length, icon: FileSearch },
    { label: "Ingestion Jobs", value: jobs.data?.length, icon: DatabaseZap },
  ];

  return (
    <>
      <PageHeader
        title="Dashboard"
        description="A shared operations view for movement memory, campaign dossiers, resources, public-interest intelligence, research requests, and ingestion work."
      />

      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
        {stats.map((stat) => (
          <Card key={stat.label}>
            <CardHeader className="flex flex-row items-center justify-between pb-2">
              <CardTitle className="text-sm font-medium">{stat.label}</CardTitle>
              <stat.icon className="size-4 text-muted-foreground" />
            </CardHeader>
            <CardContent>
              <div className="text-3xl font-semibold">{stat.value ?? "..."}</div>
            </CardContent>
          </Card>
        ))}
      </div>

      <div className="mt-6 grid gap-4 xl:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Activity className="size-4" />
              Recent Research Requests
            </CardTitle>
          </CardHeader>
          <CardContent>
            {research.isLoading ? (
              <LoadingRows />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Title</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Created</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {(research.data ?? []).slice(0, 5).map((item) => (
                    <TableRow key={item.id}>
                      <TableCell className="font-medium">{item.title}</TableCell>
                      <TableCell>
                        <StatusBadge value={item.status} />
                      </TableCell>
                      <TableCell>{formatDate(item.createdAt)}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Recent Ingestion Jobs</CardTitle>
          </CardHeader>
          <CardContent>
            {jobs.isLoading ? (
              <LoadingRows />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Source</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Created</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {(jobs.data ?? []).slice(0, 5).map((job) => (
                    <TableRow key={job.id}>
                      <TableCell className="font-medium">{job.sourceType}</TableCell>
                      <TableCell>
                        <StatusBadge value={job.status} />
                      </TableCell>
                      <TableCell>{formatDate(job.createdAt)}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </CardContent>
        </Card>
      </div>
    </>
  );
}
