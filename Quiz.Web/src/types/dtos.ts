export type QuizMode = "Binary" | "MultipleChoice";

export type QuizQuestionDto = {
  attemptId: string;
  quoteId: number;
  quoteText: string;
  mode: QuizMode | number; // if your API sends enum as number, we’ll normalize
  options: string[];
  proposedAuthorName?: string | null;
};

export type SubmitAnswerDto = {
  attemptId: string;
  answer: string;
};

export type AnswerResultDto = {
  isCorrect: boolean;
  message: string;
  correctAuthor: string;
};
export type PagedResult<T> = {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
};

export type UserListItemDto = {
  id: string;
  name: string;
  email: string;
  isDisabled: boolean;
  createdAtUtc: string;
};

export type UpsertUserDto = {
  name: string;
  email: string;
};

export type QuoteListItemDto = {
  id: number;
  text: string;
  authorName: string;
  createdAtUtc: string;
};

export type UpsertQuoteDto = {
  text: string;
  authorName: string;
};

export type AttemptListItemDto = {
  id: string;

  userId: string;
  userName: string;
  userEmail: string;

  quoteId: number;
  quoteText: string;
  correctAuthor: string;

  mode: number | QuizMode;
  answer: string;
  isCorrect: boolean;

  presentedAtUtc: string;
  answeredAtUtc: string;
};