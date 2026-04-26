import { FormEvent } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { api, visibilityOptions } from "@/lib/api";
import { EmptyState, ErrorNotice, FormField, LoadingRows, PageHeader, SelectField, StatusBadge, TextareaField, valueFromForm } from "@/pages/page-utils";

export function CampaignsPage() {
  const queryClient = useQueryClient();
  const campaigns = useQuery({ queryKey: ["campaigns"], queryFn: api.campaigns });
  const createCampaign = useMutation({
    mutationFn: api.createCampaign,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["campaigns"] });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createCampaign.mutate(
      {
        name: valueFromForm(form, "name"),
        summary: valueFromForm(form, "summary"),
        demand: valueFromForm(form, "demand"),
        status: valueFromForm(form, "status") || "Draft",
        visibility: valueFromForm(form, "visibility") as "Internal",
      },
      { onSuccess: () => form.reset() },
    );
  }

  return (
    <>
      <PageHeader title="Campaign Library" description="Campaign dossiers, demands, timelines, outcomes, lessons learned, and reusable campaign memory." />
      <div className="grid gap-4 xl:grid-cols-[minmax(0,1fr)_360px]">
        <Card>
          <CardHeader>
            <CardTitle>Dossiers</CardTitle>
          </CardHeader>
          <CardContent>
            <ErrorNotice error={campaigns.error} />
            {campaigns.isLoading ? (
              <LoadingRows />
            ) : campaigns.data?.length ? (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Name</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Timeline</TableHead>
                    <TableHead>Review</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {campaigns.data.map((campaign) => (
                    <TableRow key={campaign.id}>
                      <TableCell>
                        <div className="font-medium">{campaign.name}</div>
                        <div className="max-w-xl text-xs text-muted-foreground">{campaign.summary}</div>
                      </TableCell>
                      <TableCell>{campaign.status}</TableCell>
                      <TableCell>{campaign.timelineCount}</TableCell>
                      <TableCell>
                        <StatusBadge value={campaign.reviewStatus} />
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            ) : (
              <EmptyState>No campaign dossiers have been recorded yet.</EmptyState>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Add Campaign</CardTitle>
          </CardHeader>
          <CardContent>
            <form className="grid gap-4" onSubmit={handleSubmit}>
              <FormField label="Name" name="name" required />
              <TextareaField label="Summary" name="summary" required />
              <TextareaField label="Demand" name="demand" />
              <FormField label="Status" name="status" />
              <SelectField label="Visibility" name="visibility" options={visibilityOptions} defaultValue="Internal" />
              <ErrorNotice error={createCampaign.error} />
              <Button type="submit" disabled={createCampaign.isPending}>
                <Plus className="size-4" />
                Save campaign
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
