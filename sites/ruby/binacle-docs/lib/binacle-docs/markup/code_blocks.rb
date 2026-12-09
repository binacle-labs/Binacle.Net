# frozen_string_literal: true

require 'binacle-sites-core'
require_relative 'http_lines'

module Binacle
  module Docs
    module Markup
      # The shared code block, with the docs' language, JSON colours, wrapping, calls and folds.
      module CodeBlocks
        include Binacle::SitesCore::CodeBlocks
        include HttpLines

        # Rouge's token classes. Only JSON shows them: everything else is plain ink.
        JSON_PARTS = {
          'nl' => 'code-block__property',
          'mi' => 'code-block__number',
          'mf' => 'code-block__number',
          'p' => 'code-block__punctuation'
        }.freeze
        LANGUAGE_LABELS = { 'yml' => 'yaml' }.freeze

        private

        # A code block with data-fold starts closed, under that text.
        def name_folds(fragment)
          fragment.css('[data-fold]').each do |block|
            fold = block.wrap('<details class="disclosure"></details>').parent
            fold.prepend_child('<summary class="disclosure__summary label"></summary>')
            fold.first_element_child.content = block.remove_attribute('data-fold').value
          end
        end

        # The shared block, with the docs' language, JSON colours and wrapping on top.
        def name_docs_code_blocks(fragment)
          name_code_blocks(fragment, selector: 'pre') do |pre, code, outer|
            # A language Rouge has no lexer for stays on the code element.
            language = [outer, code].filter_map { |element| element['class'].to_s[/language-(\S+)/, 1] }.first
            mark_parts(code, language)
            code['data-lang'] = language if language
            wrap(pre) if outer.key?('data-wrap')
            head(language, outer)
          end
        end

        def mark_parts(code, language)
          code.css('span').each do |span|
            part = JSON_PARTS[span['class']] if language == 'json'
            if part
              span['class'] = part
            else
              span.replace(span.children)
            end
          end
        end

        # One long string has no lines to scroll: it wraps at every width.
        def wrap(pre)
          add_class(pre, 'code-block__pre--wrap')
          pre['data-wrap'] = ''
        end

        # A block with no heading above it to read names its call in the markdown, in data-call. A file or a
        # field is named in data-name, in place of the language.
        def head(language, block)
          call = block['data-call']
          label = block['data-name'] || LANGUAGE_LABELS.fetch(language, language) || 'text'
          code_head(call ? http_line(badges(call)) : code_label(label))
        end
      end
    end
  end
end
