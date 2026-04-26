import { z } from "zod";

const envSchema = z.object({
  VITE_API_BASE_URL: z.string().url().optional(),
});

const env = envSchema.safeParse(import.meta.env);

export const apiBaseUrl = env.success && env.data.VITE_API_BASE_URL ? env.data.VITE_API_BASE_URL : "http://localhost:5000";

const timestampSchema = z.string();
const visibilitySchema = z.enum(["Public", "Internal", "Sensitive", "Disputed", "Outdated", "LegallyReviewed"]);
const reviewStatusSchema = z.enum(["Draft", "Unverified", "InReview", "Verified", "Disputed", "Outdated", "Retracted"]);
const confidenceSchema = z.enum(["Unknown", "Low", "Medium", "High"]);
const entityTypeSchema = z.enum(["Organisation", "Company", "PublicBody", "Institution", "LobbyGroup", "PersonPublicRole", "Campaign", "Contract", "Other"]);
const researchStatusSchema = z.enum(["Submitted", "Triaged", "InProgress", "Blocked", "ReadyForReview", "Published", "Closed"]);
const ingestionStatusSchema = z.enum(["Requested", "Running", "Completed", "Failed", "Cancelled"]);

export const movementSchema = z.object({
  id: z.string(),
  name: z.string(),
  summary: z.string(),
  kind: z.string(),
  websiteUrl: z.string().nullable(),
  visibility: visibilitySchema,
  reviewStatus: reviewStatusSchema,
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export const campaignSchema = z.object({
  id: z.string(),
  name: z.string(),
  summary: z.string(),
  demand: z.string(),
  status: z.string(),
  visibility: visibilitySchema,
  reviewStatus: reviewStatusSchema,
  timelineCount: z.number(),
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export const resourceSchema = z.object({
  id: z.string(),
  title: z.string(),
  summary: z.string(),
  resourceType: z.string(),
  language: z.string(),
  visibility: visibilitySchema,
  reviewStatus: reviewStatusSchema,
  versionCount: z.number(),
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export const entitySchema = z.object({
  id: z.string(),
  name: z.string(),
  entityType: entityTypeSchema,
  jurisdiction: z.string(),
  description: z.string(),
  publicRole: z.string().nullable(),
  visibility: visibilitySchema,
  reviewStatus: reviewStatusSchema,
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export const claimSchema = z.object({
  id: z.string(),
  subjectEntityId: z.string().nullable(),
  subjectEntityName: z.string().nullable(),
  statement: z.string(),
  interpretation: z.string().nullable(),
  confidence: confidenceSchema,
  visibility: visibilitySchema,
  reviewStatus: reviewStatusSchema,
  evidenceCount: z.number(),
  correctionNotes: z.string().nullable(),
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export const researchRequestSchema = z.object({
  id: z.string(),
  title: z.string(),
  question: z.string(),
  context: z.string(),
  requestedBy: z.string(),
  status: researchStatusSchema,
  visibility: visibilitySchema,
  reviewStatus: reviewStatusSchema,
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export const ingestionJobSchema = z.object({
  id: z.string(),
  sourceType: z.string(),
  target: z.string(),
  parametersJson: z.string(),
  requestedBy: z.string(),
  status: ingestionStatusSchema,
  startedAt: timestampSchema.nullable(),
  completedAt: timestampSchema.nullable(),
  resultSummary: z.string().nullable(),
  createdAt: timestampSchema,
  updatedAt: timestampSchema,
});

export type Movement = z.infer<typeof movementSchema>;
export type Campaign = z.infer<typeof campaignSchema>;
export type Resource = z.infer<typeof resourceSchema>;
export type PublicEntity = z.infer<typeof entitySchema>;
export type Claim = z.infer<typeof claimSchema>;
export type ResearchRequest = z.infer<typeof researchRequestSchema>;
export type IngestionJob = z.infer<typeof ingestionJobSchema>;
export type VisibilityLevel = z.infer<typeof visibilitySchema>;
export type EntityType = z.infer<typeof entityTypeSchema>;

async function request<T>(path: string, schema: z.ZodType<T>, init?: RequestInit): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...init?.headers,
    },
  });

  if (!response.ok) {
    const body = await response.text();
    throw new Error(body || `${response.status} ${response.statusText}`);
  }

  const data = await response.json();
  return schema.parse(data);
}

function post<T>(path: string, schema: z.ZodType<T>, body: unknown) {
  return request(path, schema, {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export const api = {
  movements: () => request("/api/movements", z.array(movementSchema)),
  createMovement: (body: { name: string; summary: string; kind: string; websiteUrl?: string | null; visibility: VisibilityLevel }) =>
    post("/api/movements", movementSchema, body),
  campaigns: () => request("/api/campaigns", z.array(campaignSchema)),
  createCampaign: (body: { name: string; summary: string; demand: string; status: string; visibility: VisibilityLevel }) =>
    post("/api/campaigns", campaignSchema, body),
  resources: () => request("/api/resources", z.array(resourceSchema)),
  createResource: (body: { title: string; summary: string; resourceType: string; language: string; visibility: VisibilityLevel }) =>
    post("/api/resources", resourceSchema, body),
  entities: () => request("/api/intelligence/entities", z.array(entitySchema)),
  createEntity: (body: { name: string; entityType: EntityType; jurisdiction: string; description: string; publicRole?: string | null; visibility: VisibilityLevel }) =>
    post("/api/intelligence/entities", entitySchema, body),
  claims: () => request("/api/intelligence/claims", z.array(claimSchema)),
  researchRequests: () => request("/api/research/requests", z.array(researchRequestSchema)),
  createResearchRequest: (body: { title: string; question: string; context: string; requestedBy: string; visibility: VisibilityLevel }) =>
    post("/api/research/requests", researchRequestSchema, body),
  ingestionJobs: () => request("/api/ingestion/jobs", z.array(ingestionJobSchema)),
  createIngestionJob: (body: { sourceType: string; target: string; parametersJson: string; requestedBy: string }) =>
    post("/api/ingestion/jobs", ingestionJobSchema, body),
};

export const visibilityOptions: VisibilityLevel[] = ["Internal", "Public", "Sensitive", "Disputed", "Outdated", "LegallyReviewed"];
export const entityTypeOptions: EntityType[] = ["Organisation", "Company", "PublicBody", "Institution", "LobbyGroup", "PersonPublicRole", "Campaign", "Contract", "Other"];
