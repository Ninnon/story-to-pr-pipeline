# Devil's advocate checklist

- [ ] Acceptance criteria each map to a test or explicit manual check
- [ ] API errors and validation covered
- [ ] UI empty/loading/error states defined
- [ ] Scope matches story; no drive-by refactors
- [ ] Security: no auth bypass assumptions; no sensitive data logged
- [ ] Performance acceptable for expected list sizes
- [ ] Rollback story clear (feature-flag or revert PR)
- [ ] Spec updated with changes from this review