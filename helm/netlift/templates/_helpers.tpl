{{/*
Common labels
*/}}
{{- define "netlift.labels" -}}
app.kubernetes.io/managed-by: {{ .Release.Service }}
app.kubernetes.io/part-of: netlift
helm.sh/chart: {{ .Chart.Name }}-{{ .Chart.Version }}
{{- end }}

{{/*
Service labels
*/}}
{{- define "netlift.serviceLabels" -}}
{{ include "netlift.labels" . }}
app.kubernetes.io/name: {{ .serviceName }}
app.kubernetes.io/instance: {{ .Release.Name }}-{{ .serviceName }}
{{- end }}

{{/*
Image name
*/}}
{{- define "netlift.image" -}}
{{ .global.imageRegistry }}/{{ .image.repository }}:{{ .image.tag }}
{{- end }}
