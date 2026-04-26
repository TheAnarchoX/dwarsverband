import { FormEvent } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Send } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { api, visibilityOptions } from "@/lib/api";
import { EmptyState, ErrorNotice, FormField, LoadingRows, PageHeader, SelectField, StatusBadge, TextareaField, valueFromForm } from "@/pages/page-utils";

export function ResearchDeskPage() {
  const queryClient = useQueryClient();
  const requests = useQuery({ queryKey: ["research-requests"], queryFn: api.researchRequests });
  const createRequest = useMutation({
    mutationFn: api.createResearchRequest,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["research-requests"] });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createRequest.mutate(
      {
        title: valueFromForm(form, "title"),
        question: valueFromForm(form, "question"),
        context: valueFromForm(form, "context"),
        requestedBy: valueFromForm(form, "requestedBy"),
        visibility: valueFromForm(form, "visibility") as "Internal",
      },
      { onSuccess: () => form.reset() },
    );
  }

  return (
    <>
      <PageHeader title="Research Desk" description="Structured research requests, triage state, source collection, extraction, review, and publication workflow." />
      <div className="grid gap-4 xl:grid-cols-[minmax(0,1fr)_380px]">
        <Card>
          <CardHeader>
            <CardTitle>Requests</CardTitle>
          </CardHeader>
          <CardContent>
            <ErrorNotice error={requests.error} />
            {requests.isLoading ? (
              <LoadingRows />
            ) : requests.data?.length ? (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Title</TableHead>
                    <TableHead>Requested by</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Review</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {requests.data.map((request) => (
                    <TableRow key={request.id}>
                      <TableCell>
                        <div className="font-medium">{request.title}</div>
                        <div className="max-w-xl text-xs text-muted-foreground">{request.question}</div>
                      </TableCell>
                      <TableCell>{request.requestedBy}</TableCell>
                      <TableCell>
                        <StatusBadge value={request.status} />
                      </TableCell>
                      <TableCell>
                        <StatusBadge value={request.reviewStatus} />
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            ) : (
              <EmptyState>No research requests have been submitted yet.</EmptyState>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Submit Request</CardTitle>
          </CardHeader>
          <CardContent>
            <form className="grid gap-4" onSubmit={handleSubmit}>
              <FormField label="Title" name="title" required />
              <TextareaField label="Question" name="question" required />
              <TextareaField label="Context" name="context" />
              <FormField label="Requested by" name="requestedBy" required />
              <SelectField label="Visibility" name="visibility" options={visibilityOptions} defaultValue="Internal" />
              <ErrorNotice error={createRequest.error} />
              <Button type="submit" disabled={createRequest.isPending}>
                <Send className="size-4" />
                Submit request
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
