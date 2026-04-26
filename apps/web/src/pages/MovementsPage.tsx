import { FormEvent } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { api, visibilityOptions } from "@/lib/api";
import { EmptyState, ErrorNotice, FormField, LoadingRows, nullableValueFromForm, PageHeader, SelectField, StatusBadge, TextareaField, valueFromForm } from "@/pages/page-utils";

export function MovementsPage() {
  const queryClient = useQueryClient();
  const movements = useQuery({ queryKey: ["movements"], queryFn: api.movements });
  const createMovement = useMutation({
    mutationFn: api.createMovement,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["movements"] });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createMovement.mutate(
      {
        name: valueFromForm(form, "name"),
        summary: valueFromForm(form, "summary"),
        kind: valueFromForm(form, "kind"),
        websiteUrl: nullableValueFromForm(form, "websiteUrl"),
        visibility: valueFromForm(form, "visibility") as "Internal",
      },
      { onSuccess: () => form.reset() },
    );
  }

  return (
    <>
      <PageHeader title="Movement Map" description="Organisations, collectives, coalitions, chapters, funds, support groups, and other movement infrastructure." />
      <div className="grid gap-4 xl:grid-cols-[minmax(0,1fr)_360px]">
        <Card>
          <CardHeader>
            <CardTitle>Organisations</CardTitle>
          </CardHeader>
          <CardContent>
            <ErrorNotice error={movements.error} />
            {movements.isLoading ? (
              <LoadingRows />
            ) : movements.data?.length ? (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Name</TableHead>
                    <TableHead>Kind</TableHead>
                    <TableHead>Visibility</TableHead>
                    <TableHead>Review</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {movements.data.map((movement) => (
                    <TableRow key={movement.id}>
                      <TableCell>
                        <div className="font-medium">{movement.name}</div>
                        <div className="max-w-xl text-xs text-muted-foreground">{movement.summary}</div>
                      </TableCell>
                      <TableCell>{movement.kind}</TableCell>
                      <TableCell>
                        <StatusBadge value={movement.visibility} />
                      </TableCell>
                      <TableCell>
                        <StatusBadge value={movement.reviewStatus} />
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            ) : (
              <EmptyState>No movement organisations have been recorded yet.</EmptyState>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Add Organisation</CardTitle>
          </CardHeader>
          <CardContent>
            <form className="grid gap-4" onSubmit={handleSubmit}>
              <FormField label="Name" name="name" required />
              <TextareaField label="Summary" name="summary" required />
              <FormField label="Kind" name="kind" required />
              <FormField label="Website URL" name="websiteUrl" />
              <SelectField label="Visibility" name="visibility" options={visibilityOptions} defaultValue="Internal" />
              <ErrorNotice error={createMovement.error} />
              <Button type="submit" disabled={createMovement.isPending}>
                <Plus className="size-4" />
                Save organisation
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
