import { FormEvent } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Play } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { api } from "@/lib/api";
import { EmptyState, ErrorNotice, FormField, LoadingRows, PageHeader, StatusBadge, TextareaField, valueFromForm } from "@/pages/page-utils";

export function IngestionJobsPage() {
  const queryClient = useQueryClient();
  const jobs = useQuery({ queryKey: ["ingestion-jobs"], queryFn: api.ingestionJobs });
  const createJob = useMutation({
    mutationFn: api.createIngestionJob,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["ingestion-jobs"] });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createJob.mutate(
      {
        sourceType: valueFromForm(form, "sourceType"),
        target: valueFromForm(form, "target"),
        parametersJson: valueFromForm(form, "parametersJson") || "{}",
        requestedBy: valueFromForm(form, "requestedBy"),
      },
      { onSuccess: () => form.reset() },
    );
  }

  return (
    <>
      <PageHeader title="Ingestion Jobs" description="Public-source ingestion requests for Python workers, with polite fetching foundations and source metadata." />
      <div className="grid gap-4 xl:grid-cols-[minmax(0,1fr)_380px]">
        <Card>
          <CardHeader>
            <CardTitle>Jobs</CardTitle>
          </CardHeader>
          <CardContent>
            <ErrorNotice error={jobs.error} />
            {jobs.isLoading ? (
              <LoadingRows />
            ) : jobs.data?.length ? (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Source</TableHead>
                    <TableHead>Target</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Requested by</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {jobs.data.map((job) => (
                    <TableRow key={job.id}>
                      <TableCell className="font-medium">{job.sourceType}</TableCell>
                      <TableCell className="max-w-md truncate">{job.target}</TableCell>
                      <TableCell>
                        <StatusBadge value={job.status} />
                      </TableCell>
                      <TableCell>{job.requestedBy}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            ) : (
              <EmptyState>No ingestion jobs have been requested yet.</EmptyState>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Request Job</CardTitle>
          </CardHeader>
          <CardContent>
            <form className="grid gap-4" onSubmit={handleSubmit}>
              <FormField label="Source type" name="sourceType" required />
              <FormField label="Target" name="target" required />
              <TextareaField label="Parameters JSON" name="parametersJson" />
              <FormField label="Requested by" name="requestedBy" required />
              <ErrorNotice error={createJob.error} />
              <Button type="submit" disabled={createJob.isPending}>
                <Play className="size-4" />
                Queue job
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
