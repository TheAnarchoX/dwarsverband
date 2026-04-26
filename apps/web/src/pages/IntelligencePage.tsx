import { FormEvent } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { api, entityTypeOptions, visibilityOptions } from "@/lib/api";
import { EmptyState, ErrorNotice, FormField, LoadingRows, PageHeader, SelectField, StatusBadge, TextareaField, valueFromForm } from "@/pages/page-utils";

export function IntelligencePage() {
  const queryClient = useQueryClient();
  const entities = useQuery({ queryKey: ["entities"], queryFn: api.entities });
  const claims = useQuery({ queryKey: ["claims"], queryFn: api.claims });
  const createEntity = useMutation({
    mutationFn: api.createEntity,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["entities"] });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createEntity.mutate(
      {
        name: valueFromForm(form, "name"),
        entityType: valueFromForm(form, "entityType") as "Other",
        jurisdiction: valueFromForm(form, "jurisdiction") || "NL",
        description: valueFromForm(form, "description"),
        publicRole: valueFromForm(form, "publicRole") || null,
        visibility: valueFromForm(form, "visibility") as "Internal",
      },
      { onSuccess: () => form.reset() },
    );
  }

  return (
    <>
      <PageHeader
        title="Intelligence Graph"
        description="Public-interest entities, relationships, source-backed claims, confidence levels, review state, and correction metadata."
      />
      <Tabs defaultValue="entities">
        <TabsList>
          <TabsTrigger value="entities">Entities</TabsTrigger>
          <TabsTrigger value="claims">Claims</TabsTrigger>
        </TabsList>

        <TabsContent value="entities">
          <div className="grid gap-4 xl:grid-cols-[minmax(0,1fr)_360px]">
            <Card>
              <CardHeader>
                <CardTitle>Public-Interest Entities</CardTitle>
              </CardHeader>
              <CardContent>
                <ErrorNotice error={entities.error} />
                {entities.isLoading ? (
                  <LoadingRows />
                ) : entities.data?.length ? (
                  <Table>
                    <TableHeader>
                      <TableRow>
                        <TableHead>Name</TableHead>
                        <TableHead>Type</TableHead>
                        <TableHead>Jurisdiction</TableHead>
                        <TableHead>Visibility</TableHead>
                        <TableHead>Review</TableHead>
                      </TableRow>
                    </TableHeader>
                    <TableBody>
                      {entities.data.map((entity) => (
                        <TableRow key={entity.id}>
                          <TableCell>
                            <div className="font-medium">{entity.name}</div>
                            <div className="max-w-xl text-xs text-muted-foreground">{entity.description}</div>
                          </TableCell>
                          <TableCell>{entity.entityType}</TableCell>
                          <TableCell>{entity.jurisdiction}</TableCell>
                          <TableCell>
                            <StatusBadge value={entity.visibility} />
                          </TableCell>
                          <TableCell>
                            <StatusBadge value={entity.reviewStatus} />
                          </TableCell>
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                ) : (
                  <EmptyState>No public-interest entities have been recorded yet.</EmptyState>
                )}
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle>Add Entity</CardTitle>
              </CardHeader>
              <CardContent>
                <form className="grid gap-4" onSubmit={handleSubmit}>
                  <FormField label="Name" name="name" required />
                  <SelectField label="Entity type" name="entityType" options={entityTypeOptions} defaultValue="Other" />
                  <FormField label="Jurisdiction" name="jurisdiction" />
                  <TextareaField label="Description" name="description" />
                  <FormField label="Public role" name="publicRole" />
                  <SelectField label="Visibility" name="visibility" options={visibilityOptions} defaultValue="Internal" />
                  <ErrorNotice error={createEntity.error} />
                  <Button type="submit" disabled={createEntity.isPending}>
                    <Plus className="size-4" />
                    Save entity
                  </Button>
                </form>
              </CardContent>
            </Card>
          </div>
        </TabsContent>

        <TabsContent value="claims">
          <Card>
            <CardHeader>
              <CardTitle>Claims</CardTitle>
            </CardHeader>
            <CardContent>
              <ErrorNotice error={claims.error} />
              {claims.isLoading ? (
                <LoadingRows />
              ) : claims.data?.length ? (
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Statement</TableHead>
                      <TableHead>Subject</TableHead>
                      <TableHead>Evidence</TableHead>
                      <TableHead>Confidence</TableHead>
                      <TableHead>Review</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {claims.data.map((claim) => (
                      <TableRow key={claim.id}>
                        <TableCell>
                          <div className="max-w-2xl font-medium">{claim.statement}</div>
                          {claim.interpretation ? <div className="mt-1 text-xs text-muted-foreground">{claim.interpretation}</div> : null}
                        </TableCell>
                        <TableCell>{claim.subjectEntityName ?? "Unlinked"}</TableCell>
                        <TableCell>{claim.evidenceCount}</TableCell>
                        <TableCell>{claim.confidence}</TableCell>
                        <TableCell>
                          <StatusBadge value={claim.reviewStatus} />
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              ) : (
                <EmptyState>No claims have been recorded yet.</EmptyState>
              )}
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </>
  );
}
