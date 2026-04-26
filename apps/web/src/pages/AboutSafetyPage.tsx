import { ShieldCheck } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { PageHeader } from "@/pages/page-utils";

const principles = [
  "Lawful civic action, democratic organising, and public-interest research only.",
  "No private addresses, private phone numbers, family details, private schedules, stalking, harassment, or intimidation.",
  "People are represented only in public or professional capacity, with strict data minimisation.",
  "Factual claims must be source-backed or clearly marked as draft or unverified.",
  "Facts, evidence, interpretation, correction notes, review status, confidence, and visibility are separate fields.",
  "Public, internal, sensitive, disputed, outdated, and legally reviewed material are distinct visibility states.",
  "No organisation is shown as endorsing a campaign unless that relationship is explicitly recorded.",
];

export function AboutSafetyPage() {
  return (
    <>
      <PageHeader title="Safety Principles" description="The platform is designed as lawful civic infrastructure, not a social network or targeting system." />
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <ShieldCheck className="size-5 text-primary" />
            Governance Baseline
          </CardTitle>
        </CardHeader>
        <CardContent>
          <ul className="grid gap-3 text-sm leading-6">
            {principles.map((principle) => (
              <li key={principle} className="rounded-md border bg-white p-3">
                {principle}
              </li>
            ))}
          </ul>
        </CardContent>
      </Card>
    </>
  );
}
