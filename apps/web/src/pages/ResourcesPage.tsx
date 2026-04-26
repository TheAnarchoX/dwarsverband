import { FormEvent } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { api, visibilityOptions } from "@/lib/api";
import { EmptyState, ErrorNotice, FormField, LoadingRows, PageHeader, SelectField, StatusBadge, TextareaField, valueFromForm } from "@/pages/page-utils";

export function ResourcesPage() {
  const queryClient = useQueryClient();
  const resources = useQuery({ queryKey: ["resources"], queryFn: api.resources });
  const createResource = useMutation({
    mutationFn: api.createResource,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["resources"] });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createResource.mutate(
      {
        title: valueFromForm(form, "title"),
        summary: valueFromForm(form, "summary"),
        resourceType: valueFromForm(form, "resourceType"),
        language: valueFromForm(form, "language") || "nl",
        visibility: valueFromForm(form, "visibility") as "Internal",
      },
      { onSuccess: () => form.reset() },
    );
  }

  return (
    <>
      <PageHeader title="Resource Commons" description="Templates, guides, playbooks, explainers, checklists, and facilitation formats that can be reused across campaigns." />
      <div className="grid gap-4 xl:grid-cols-[minmax(0,1fr)_360px]">
        <Card>
          <CardHeader>
            <CardTitle>Resources</CardTitle>
          </CardHeader>
          <CardContent>
            <ErrorNotice error={resources.error} />
            {resources.isLoading ? (
              <LoadingRows />
            ) : resources.data?.length ? (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Title</TableHead>
                    <TableHead>Type</TableHead>
                    <TableHead>Language</TableHead>
                    <TableHead>Versions</TableHead>
                    <TableHead>Review</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {resources.data.map((resource) => (
                    <TableRow key={resource.id}>
                      <TableCell>
                        <div className="font-medium">{resource.title}</div>
                        <div className="max-w-xl text-xs text-muted-foreground">{resource.summary}</div>
                      </TableCell>
                      <TableCell>{resource.resourceType}</TableCell>
                      <TableCell>{resource.language}</TableCell>
                      <TableCell>{resource.versionCount}</TableCell>
                      <TableCell>
                        <StatusBadge value={resource.reviewStatus} />
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            ) : (
              <EmptyState>No shared resources have been recorded yet.</EmptyState>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Add Resource</CardTitle>
          </CardHeader>
          <CardContent>
            <form className="grid gap-4" onSubmit={handleSubmit}>
              <FormField label="Title" name="title" required />
              <TextareaField label="Summary" name="summary" required />
              <FormField label="Resource type" name="resourceType" required />
              <FormField label="Language" name="language" />
              <SelectField label="Visibility" name="visibility" options={visibilityOptions} defaultValue="Internal" />
              <ErrorNotice error={createResource.error} />
              <Button type="submit" disabled={createResource.isPending}>
                <Plus className="size-4" />
                Save resource
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
